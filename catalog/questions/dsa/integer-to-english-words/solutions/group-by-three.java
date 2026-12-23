class Solution {
    private static final String[] ONES = {"", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"};
    private static final String[] TEENS = {"Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen",
                                           "Sixteen", "Seventeen", "Eighteen", "Nineteen"};
    private static final String[] TENS = {"", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"};
    private static final int[] VALUES = {1000000000, 1000000, 1000};
    private static final String[] SCALES = {"Billion", "Million", "Thousand"};

    public String numberToWords(int num) {
        if (num == 0) return "Zero";
        List<String> parts = new ArrayList<>();
        int rest = num;
        for (int i = 0; i < SCALES.length; i++) {
            int block = rest / VALUES[i];
            rest %= VALUES[i];
            if (block > 0) {
                String spelled = belowThousand(block);
                String said = spelled + " " + SCALES[i];
                parts.add(said);
            }
        }
        int block = rest;
        if (block > 0) {
            String last = belowThousand(block); // no scale word
            parts.add(last);
        }
        return String.join(" ", parts);
    }

    private String belowThousand(int n) {
        int hundreds = n / 100;
        int tail = n % 100;
        int tens = tail / 10;
        int ones = tail % 10;
        List<String> words = new ArrayList<>();
        if (hundreds > 0) {
            words.add(ONES[hundreds]);
            words.add("Hundred");
        }
        if (tail >= 20) {
            words.add(TENS[tens]);
            if (ones > 0) words.add(ONES[ones]);
        } else if (tail >= 10) {
            words.add(TEENS[ones]);
        } else if (tail > 0) {
            words.add(ONES[ones]);
        }
        String text = String.join(" ", words);
        return text;
    }
}
