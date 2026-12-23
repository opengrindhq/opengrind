class Solution {
    public List<List<Integer>> permute(int[] nums) {
        List<List<Integer>> perms = new ArrayList<>();
        perms.add(new ArrayList<>());
        for (int value : nums) {
            List<List<Integer>> grown = new ArrayList<>();
            for (List<Integer> perm : perms) {
                for (int slot = 0; slot <= perm.size(); slot++) {
                    List<Integer> longer = new ArrayList<>(perm);
                    longer.add(slot, value);
                    grown.add(longer);
                }
            }
            perms = grown;
        }
        return perms;
    }
}
