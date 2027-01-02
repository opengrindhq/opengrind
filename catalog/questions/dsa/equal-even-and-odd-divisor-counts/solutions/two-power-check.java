class Solution {
    public boolean[] splitTeamsEqually(int[] numbers) {
        boolean[] result = new boolean[numbers.length];
        for (int i = 0; i < numbers.length; i++) {
            int n = numbers[i];
            int byTwo = n % 2;    // 0 when doubling the odd divisors gives divisors of n
            int byFour = n % 4;   // 0 when doubling them a second time does too
            result[i] = byTwo == 0 && byFour != 0;
        }
        return result;
    }
}
