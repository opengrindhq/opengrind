class Solution {
    public int[] fullBloomFlowers(int[][] flowers, int[] people) {
        int n = flowers.length;
        int[] starts = new int[n];
        int[] ends = new int[n];
        for (int i = 0; i < n; i++) {
            starts[i] = flowers[i][0];
            ends[i] = flowers[i][1];
        }
        Arrays.sort(starts);
        Arrays.sort(ends);
        int[] answer = new int[people.length];
        for (int i = 0; i < people.length; i++) {
            int t = people[i];
            int started = countAtMost(starts, t);
            int ended = countBelow(ends, t);  // a flower that ends on day t is still in bloom
            int inBloom = started - ended;
            answer[i] = inBloom;
        }
        return answer;
    }

    // How many of the sorted days are at or before t.
    private static int countAtMost(int[] days, int t) {
        int lo = 0, hi = days.length;  // days before lo count, days from hi on don't
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (days[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // How many of the sorted days are before t.
    private static int countBelow(int[] days, int t) {
        int lo = 0, hi = days.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (days[mid] < t) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
