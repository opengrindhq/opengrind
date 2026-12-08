class Solution {
    public List<List<Integer>> findSolution(CustomFunction fn, int z) {
        List<List<Integer>> answers = new ArrayList<>();
        int x = 1, y = 1000;
        while (x <= 1000 && y >= 1) {
            int value = fn.f(x, y);
            if (value < z) {
                x++;
            } else if (value > z) {
                y--;
            } else {
                answers.add(Arrays.asList(x, y));
                x++;
                y--;
            }
        }
        return answers;
    }
}
