class Solution {
    public int[] findNumbers(int[] nums) {
        TreeSet<Integer> found = new TreeSet<>();
        for (int n : nums) {
            String s = String.valueOf(n);
            if (s.indexOf('1') >= 0 && s.indexOf('2') >= 0 && s.indexOf('3') >= 0) {
                found.add(n);
            }
        }
        return found.stream().mapToInt(Integer::intValue).toArray();
    }
}
