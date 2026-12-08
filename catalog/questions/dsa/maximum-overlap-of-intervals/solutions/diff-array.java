class Solution {
    public int[] busiestPoints(int[] entries, int[] exits) {
        int max = 0;
        for (int e : exits) max = Math.max(max, e);
        int size = max + 2;
        int[] diff = new int[size];
        for (int i = 0; i < entries.length; i++) {
            diff[entries[i]]++;
            diff[exits[i] + 1]--;
        }
        int best = -1, count = 0;
        List<Integer> result = new ArrayList<>();
        for (int t = 0; t < size - 1; t++) {
            count += diff[t];
            if (count > best) {
                best = count;
                result.clear();
                result.add(t);
            } else if (count == best) {
                result.add(t);
            }
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
