class Solution {
    public List<List<Integer>> findSolution(CustomFunction fn, int z) {
        List<List<Integer>> answers = new ArrayList<>();
        for (int x = 1; x <= 1000; x++) {
            int low = 1, high = 1000;
            while (low <= high) {
                int mid = (low + high) / 2;
                int value = fn.f(x, mid);
                if (value < z) {
                    low = mid + 1;
                } else if (value > z) {
                    high = mid - 1;
                } else {
                    answers.add(Arrays.asList(x, mid));
                    break;
                }
            }
        }
        return answers;
    }
}
