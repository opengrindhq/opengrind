class Solution {
    public List<List<Integer>> pairs(CustomFunction fn, int z) {
        List<List<Integer>> out = new ArrayList<>();
        for (int x = 1; x <= z; x++) {
            for (int y = 1; y <= z; y++) {
                if (fn.f(x, y) == z) out.add(Arrays.asList(x, y));
            }
        }
        return out;
    }
}
