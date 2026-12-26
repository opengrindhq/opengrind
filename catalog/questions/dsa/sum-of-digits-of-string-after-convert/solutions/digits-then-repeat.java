class Solution {
    public int getLucky(String s, int k) {
        StringBuilder digits = new StringBuilder();
        for (char letter : s.toCharArray()) {
            int value = letter - 'a' + 1;
            digits.append(value);
        }
        // Round 1 reads the digits from text, because the number can have 200 of them.
        int total = 0;
        for (char digit : digits.toString().toCharArray()) total += digit - '0';
        // From here on, the total is small enough to be an ordinary integer.
        for (int round = 1; round < k; round++) {
            int next_total = 0;
            for (int rest = total; rest > 0; rest /= 10) next_total += rest % 10;
            total = next_total;
        }
        return total;
    }
}
