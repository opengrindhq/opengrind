class Solution {
    public int kEmptySlots(int[] bulbs, int k) {
        int n = bulbs.length;
        boolean[] lit = new boolean[n + 1];  // lit[p]: is lamp p on? place 0 is unused
        for (int day = 1; day <= n; day++) {
            int lamp = bulbs[day - 1];
            lit[lamp] = true;
            for (int partner : new int[]{lamp - k - 1, lamp + k + 1}) {
                if (partner < 1 || partner > n || !lit[partner]) continue;
                int left = Math.min(lamp, partner), right = Math.max(lamp, partner);
                int stop = left + 1;  // the first lit lamp after the left end
                while (!lit[stop]) stop++;
                if (stop == right) return day;  // every lamp between them is dark
            }
        }
        return -1;
    }
}
