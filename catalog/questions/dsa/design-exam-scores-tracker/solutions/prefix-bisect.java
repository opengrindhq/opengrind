class ExamTracker {
    private final int[] times = new int[100000];
    private final int[] prefix = new int[100001];
    private int count = 0;

    public void record(int time, int score) {
        times[count] = time;
        prefix[count + 1] = prefix[count] + score;
        count++;
    }

    public int totalScore(int startTime, int endTime) {
        int lo = firstAtLeast(startTime);
        int hi = firstAtLeast(endTime + 1);
        return prefix[hi] - prefix[lo];
    }

    private int firstAtLeast(int value) {
        int lo = 0, hi = count;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (times[mid] < value) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
