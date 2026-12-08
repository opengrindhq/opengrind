class Solution {
    public int[] rearrangeAlternating(int[] arr) {
        List<Integer> nonneg = new ArrayList<>();
        List<Integer> neg = new ArrayList<>();
        for (int x : arr) {
            if (x >= 0) nonneg.add(x);
            else neg.add(x);
        }
        int[] out = new int[arr.length];
        int k = 0, i = 0;
        while (i < nonneg.size() && i < neg.size()) {
            out[k++] = nonneg.get(i);
            out[k++] = neg.get(i);
            i++;
        }
        for (int j = i; j < nonneg.size(); j++) out[k++] = nonneg.get(j);
        for (int j = i; j < neg.size(); j++) out[k++] = neg.get(j);
        return out;
    }
}
