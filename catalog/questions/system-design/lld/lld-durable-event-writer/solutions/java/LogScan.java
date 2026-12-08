import java.util.ArrayList;
import java.util.List;

/** Reads records from the start of the disk and stops at the first one that is not good. */
class LogScan {
    final List<String> payloads = new ArrayList<>();
    final int end;

    LogScan(RecordCodec codec, String data) {
        int pos = 0;
        Frame frame = codec.decode(data, pos);
        while (frame != null) {
            payloads.add(frame.payload);
            pos = frame.end;
            frame = codec.decode(data, pos);
        }
        end = pos;
    }
}
