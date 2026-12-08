class Solution {
    public int[] grayCode(int n) {
        List<Integer> seq = new ArrayList<>();
        seq.add(0);
        for (int bit = 0; bit < n; bit++) {
            int top = 1 << bit;
            int size = seq.size();
            for (int i = size - 1; i >= 0; i--) {
                seq.add(seq.get(i) | top);
            }
        }
        int[] result = new int[seq.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = seq.get(i);
        }
        return result;
    }
}
