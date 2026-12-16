class Solution {
    public List<List<Integer>> subsets(int[] nums) {
        List<List<Integer>> result = new ArrayList<>();
        result.add(new ArrayList<>());
        for (int num : nums) {
            List<List<Integer>> copies = new ArrayList<>();
            for (List<Integer> subset : result) {
                List<Integer> copy = new ArrayList<>(subset);
                copy.add(num);
                copies.add(copy);
            }
            result.addAll(copies);
        }
        return result;
    }
}
