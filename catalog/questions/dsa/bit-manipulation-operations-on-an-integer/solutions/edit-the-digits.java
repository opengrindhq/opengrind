import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] bitOperations(int n, int i) {
        List<Integer> digits = new ArrayList<>(); // binary digits of n, lowest position first, long enough to reach bit i
        int rest = n;
        while (rest > 0 || digits.size() <= i) {
            digits.add(rest % 2);
            rest /= 2;
        }
        int count = 0;
        for (int digit : digits) count += digit;
        int old = digits.get(i);
        return new int[]{old, rebuild(digits, i, 1), rebuild(digits, i, 0), rebuild(digits, i, 1 - old), count};
    }

    private int rebuild(List<Integer> digits, int i, int newDigit) {
        int total = 0;
        for (int position = digits.size() - 1; position >= 0; position--) {
            int digit = position == i ? newDigit : digits.get(position);
            total = total * 2 + digit;
        }
        return total;
    }
}
