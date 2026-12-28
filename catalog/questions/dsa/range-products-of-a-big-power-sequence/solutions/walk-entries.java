import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] findProductsOfElements(long[][] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            long start = queries[i][0], end = queries[i][1], mod = queries[i][2];
            // Write out the big sequence one number at a time until the end position is reached.
            long product = 1 % mod;
            long position = 0;
            long number = 1;
            while (position <= end) {
                List<Long> powers = new ArrayList<>();
                for (int bit = 0; (number >> bit) > 0; bit++) {
                    if (((number >> bit) & 1) == 1) powers.add(1L << bit);
                }
                for (long entry : powers) {
                    if (start <= position && position <= end) product = product * entry % mod;
                    position++;
                }
                number++;
            }
            answer[i] = (int) product;
        }
        return answer;
    }
}
