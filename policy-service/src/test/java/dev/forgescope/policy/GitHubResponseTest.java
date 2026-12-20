package dev.forgescope.policy;

import java.nio.ByteBuffer;
import java.util.List;
import java.util.concurrent.Flow;
import org.junit.jupiter.api.Test;
import static org.junit.jupiter.api.Assertions.*;

class GitHubResponseTest {
    @Test void streamingLimitAppliesAcrossChunks() {
        var subscriber = GitHub.bounded(4).apply(null);
        subscriber.onSubscribe(new Flow.Subscription() {
            public void request(long count) {}
            public void cancel() {}
        });
        subscriber.onNext(List.of(ByteBuffer.wrap(new byte[3])));
        assertThrows(IllegalStateException.class,
            () -> subscriber.onNext(List.of(ByteBuffer.wrap(new byte[2]))));
    }
}
