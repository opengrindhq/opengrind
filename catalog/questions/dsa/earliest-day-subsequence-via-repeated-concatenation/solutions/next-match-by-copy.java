class Solution {
    public int earliestDay(String s, String t) {
        int n = s.length();
        List<List<Integer>> spots = new ArrayList<>();
        for (int c = 0; c < 26; c++) {
            spots.add(new ArrayList<>());
        }
        for (int i = 0; i < n; i++) {
            spots.get(s.charAt(i) - 'a').add(i);
        }
        long cur = -1;
        for (int k = 0; k < t.length(); k++) {
            List<Integer> places = spots.get(t.charAt(k) - 'a');
            if (places.isEmpty()) {
                return -1;
            }
            long base = cur + 1;
            long copy = base / n;
            int r = (int) (base % n);
            int idx = lowerBound(places, r);
            if (idx < places.size()) {
                cur = copy * n + places.get(idx);
            } else {
                cur = (copy + 1) * n + places.get(0);
            }
        }
        return (int) (cur / n + 1);
    }

    private static int lowerBound(List<Integer> list, int key) {
        int lo = 0, hi = list.size();
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (list.get(mid) < key) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
