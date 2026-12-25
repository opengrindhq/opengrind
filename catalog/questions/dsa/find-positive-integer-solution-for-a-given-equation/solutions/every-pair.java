class Solution {
    public List<List<Integer>> findSolution(CustomFunction fn, int z) {
        List<List<Integer>> answers = new ArrayList<>();
        for (int x = 1; x <= 1000; x++) {
            for (int y = 1; y <= 1000; y++) {
                if (fn.f(x, y) == z) answers.add(Arrays.asList(x, y));
            }
        }
        return answers;
    }
}
