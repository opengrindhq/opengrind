class Solution {
    private int hours, low, high;
    private int[] sleeps;
    private List<Integer> wakes;
    private int most;

    public int maxGoodWakeups(int hours, int low, int high, int[] sleeps) {
        // Try both sleeps on every night, and keep the most good wake-ups of any plan.
        this.hours = hours;
        this.low = low;
        this.high = high;
        this.sleeps = sleeps;
        wakes = new ArrayList<>();
        most = 0;
        tryFrom(0, 0);
        return most;
    }

    private void tryFrom(int night, int hour) {
        if (night == sleeps.length) {
            int good = 0;
            for (int wake : wakes) {
                if (wake >= low && wake <= high) good++;
            }
            most = Math.max(most, good);
            return;
        }
        for (int sleep : new int[]{sleeps[night], sleeps[night] - 1}) {
            int wake = (hour + sleep) % hours;
            wakes.add(wake);
            tryFrom(night + 1, wake);
            wakes.remove(wakes.size() - 1);
        }
    }
}
