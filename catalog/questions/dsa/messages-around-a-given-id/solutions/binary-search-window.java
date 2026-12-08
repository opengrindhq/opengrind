class Solution {
    public List<Integer> messagesAround(int[] ids, int target) {
        int lo = 0, hi = ids.length;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (ids[mid] < target) {
                lo = mid + 1;
            } else {
                hi = mid;
            }
        }
        int spot = lo;
        int end = spot + 5;
        if (spot < ids.length && ids[spot] == target) {
            end = spot + 6;
        }
        end = Math.min(end, ids.length);
        int start = Math.max(0, spot - 5);
        List<Integer> out = new ArrayList<>();
        for (int i = start; i < end; i++) {
            out.add(ids[i]);
        }
        return out;
    }
}
