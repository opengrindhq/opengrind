class Solution {
    public String numberToWords(int num) {
        if (num == 0) return "Zero";
        long[] values = {1000000000L, 1000000L, 1000L};
        String[] scales = {"Billion", "Million", "Thousand"};
        List<String> words = new ArrayList<>();
        long rest = num;
        for (int i = 0; i < 3; i++) {
            long group = rest / values[i];
            if (group > 0) {
                addBelowThousand((int) group, words);
                words.add(scales[i]);
            }
            rest %= values[i];
        }
        if (rest > 0) addBelowThousand((int) rest, words);
        return String.join(" ", words);
    }

    private void addBelowThousand(int n, List<String> words) {
        String[] ones = {"", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine"};
        String[] teens = {"Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen",
                          "Sixteen", "Seventeen", "Eighteen", "Nineteen"};
        String[] tens = {"", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"};
        if (n >= 100) {
            words.add(ones[n / 100]);
            words.add("Hundred");
        }
        int rest = n % 100;
        if (rest >= 20) {
            words.add(tens[rest / 10]);
            if (rest % 10 != 0) words.add(ones[rest % 10]);
        } else if (rest >= 10) {
            words.add(teens[rest - 10]);
        } else if (rest > 0) {
            words.add(ones[rest]);
        }
    }
}
