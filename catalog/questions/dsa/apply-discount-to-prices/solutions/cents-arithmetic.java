class Solution {
    public String discountPrices(String sentence, int discount) {
        long keep = 100 - discount; // cents left of every dollar
        String[] words = sentence.split(" ", -1);
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            if (isPrice(word)) {
                long cents = Long.parseLong(word.substring(1)) * keep;
                long dollars = cents / 100;
                long rest = cents % 100;
                words[i] = "$" + dollars + (rest < 10 ? ".0" : ".") + rest;
            }
        }
        return String.join(" ", words);
    }

    private boolean isPrice(String word) {
        if (word.length() < 2 || word.charAt(0) != '$') return false;
        for (int i = 1; i < word.length(); i++) {
            if (!Character.isDigit(word.charAt(i))) return false;
        }
        return true;
    }
}
