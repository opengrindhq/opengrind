class Solution {
    public String encodeNumber(int num) {
        StringBuilder bits = new StringBuilder("1");  // the number 1 in binary
        for (long value = 2; value <= (long) num + 1; value++) {
            // Add one: the 1s at the end turn to 0, and the digit before them turns to 1.
            int place = bits.length() - 1;
            while (place >= 0 && bits.charAt(place) == '1') {
                bits.setCharAt(place, '0');
                place--;
            }
            if (place >= 0) {
                bits.setCharAt(place, '1');
            } else {
                bits.insert(0, '1');  // every digit was 1, so the number grows by a digit
            }
        }
        return bits.substring(1);
    }
}
