class Solution {
    public List<Boolean> prefixesDivBy5(int[] nums) {
        List<Boolean> answer = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            StringBuilder bits = new StringBuilder();
            for (int j = 0; j <= i; j++) bits.append(nums[j]);
            java.math.BigInteger value = new java.math.BigInteger(bits.toString(), 2);
            int remainder = value.mod(java.math.BigInteger.valueOf(5)).intValue();
            answer.add(remainder == 0);
        }
        return answer;
    }
}
