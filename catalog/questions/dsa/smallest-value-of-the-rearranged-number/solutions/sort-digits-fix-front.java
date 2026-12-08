class Solution {
    public long smallestNumber(long num) {
        if (num == 0) return 0;
        char[] digits = Long.toString(Math.abs(num)).toCharArray();
        Arrays.sort(digits);
        if (num < 0) {
            // The bigger the size of a negative number, the smaller its value.
            return -Long.parseLong(new StringBuilder(new String(digits)).reverse().toString());
        }
        int first = 0;
        while (digits[first] == '0') first++;
        char lead = digits[first];
        StringBuilder rest = new StringBuilder();
        for (int i = 0; i < digits.length; i++) {
            if (i != first) rest.append(digits[i]);
        }
        return Long.parseLong(lead + rest.toString());
    }
}
