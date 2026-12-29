class Solution {
    public int maxGoodWakeups(int hours, int low, int high, int[] sleeps) {
        // best[hour] is the most good wake-ups among the plans so far that end at this hour, or -1 if none does.
        int[] best = new int[hours];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int night = 0; night < sleeps.length; night++) {
            int full = sleeps[night];
            int[] before = best;
            best = new int[hours];
            Arrays.fill(best, -1);
            for (int hour = 0; hour < hours; hour++) {
                if (before[hour] < 0) continue;
                for (int sleep : new int[]{full, full - 1}) {
                    int wake = (hour + sleep) % hours;
                    int gain = (wake >= low && wake <= high) ? 1 : 0;
                    int total = before[hour] + gain;
                    int held = best[wake];
                    best[wake] = Math.max(held, total);
                }
            }
        }
        int answer = 0;
        for (int count : best) answer = Math.max(answer, count);
        return answer;
    }
}
