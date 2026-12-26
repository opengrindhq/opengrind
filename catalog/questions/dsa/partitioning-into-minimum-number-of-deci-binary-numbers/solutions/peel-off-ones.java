import java.util.Arrays;

class Solution {
    public int minPartitions(String n) {
        int[] digits = new int[n.length()];
        for (int i = 0; i < digits.length; i++) digits[i] = n.charAt(i) - '0';
        int rounds = 0;
        while (Arrays.stream(digits).anyMatch(d -> d > 0)) {
            int[] piece = new int[digits.length];
            for (int i = 0; i < digits.length; i++) piece[i] = digits[i] > 0 ? 1 : 0;
            for (int i = 0; i < digits.length; i++) digits[i] -= piece[i];
            rounds++;
        }
        return rounds;
    }
}
