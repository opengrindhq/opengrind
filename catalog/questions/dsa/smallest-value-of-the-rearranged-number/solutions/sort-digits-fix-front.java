class Solution {
    public long smallestNumber(long num) {
        if (num == 0) return 0;
        char[] written = Long.toString(Math.abs(num)).toCharArray();
        Arrays.sort(written);
        String digits = new String(written);
        if (num < 0) {
            // The bigger the size of a negative number, the smaller its value.
            digits = new StringBuilder(digits).reverse().toString();
        } else {
            int first = 0;
            char lead = digits.charAt(first);
            while (lead == '0') {  // a zero can't lead
                first++;
                lead = digits.charAt(first);
            }
            digits = lead + digits.substring(0, first) + digits.substring(first + 1);
        }
        long size = 0;
        long place = Math.round(Math.pow(10, digits.length() - 1));
        for (char digit : digits.toCharArray()) {
            long worth = (digit - '0') * place;
            size += worth;
            place /= 10;
        }
        return num < 0 ? -size : size;
    }
}
