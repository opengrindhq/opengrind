import java.util.HashSet;
import java.util.Set;

class UploadPrefix {
    private final int n;
    private final Set<Integer> uploaded = new HashSet<>();

    public UploadPrefix(int n) {
        this.n = n;
    }

    public void upload(int video) {
        uploaded.add(video);
    }

    public int longest() {
        int i = 0;
        while (i < n && uploaded.contains(i + 1)) i++;
        return i;
    }
}
