class Solution {
    public int smallestUnreachableOr(int[] nums) {
        Set<Integer> present = new HashSet<>();
        for (int v : nums) present.add(v);
        int power = 1;
        while (present.contains(power)) power *= 2;
        return power;
    }
}
