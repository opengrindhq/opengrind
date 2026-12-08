class Solution {
    public boolean[] splitTeamsEqually(int[] numbers) {
        boolean[] result = new boolean[numbers.length];
        for (int i = 0; i < numbers.length; i++) {
            int n = numbers[i];
            result[i] = n % 2 == 0 && n % 4 != 0;
        }
        return result;
    }
}
