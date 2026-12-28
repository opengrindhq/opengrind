class Solution {
    public List<Integer> circularPermutation(int n, int start) {
        List<Integer> res = new ArrayList<>();
        for (int i = 0; i < (1 << n); i++) {
            int half = i >> 1;
            int code = i ^ half;
            int value = start ^ code;
            res.add(value);
        }
        return res;
    }
}
