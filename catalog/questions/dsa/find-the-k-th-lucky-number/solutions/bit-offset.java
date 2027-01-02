class Solution {
    public String kthLuckyNumber(int k) {
        long place = k + 1L;
        StringBuilder digits = new StringBuilder();
        while (place > 1) {
            char digit = place % 2 == 1 ? '7' : '4';
            digits.append(digit);
            place /= 2;
        }
        return digits.reverse().toString();
    }
}
