class Solution {
    public String discountPrices(String sentence, int discount) {
        long keep = 100 - discount;
        int start = 0;
        while (start < sentence.length()) {
            int end = start;
            while (end < sentence.length() && sentence.charAt(end) != ' ') end++;
            String word = sentence.substring(start, end);
            String newWord = word;
            if (isPrice(word)) {
                long cents = Long.parseLong(word.substring(1)) * keep;
                long rest = cents % 100;
                newWord = "$" + cents / 100 + (rest < 10 ? ".0" : ".") + rest;
                String front = sentence.substring(0, start);
                String back = sentence.substring(end);
                sentence = front + newWord + back; // copies every character
            }
            start += newWord.length() + 1; // past the new word and its space
        }
        return sentence;
    }

    private boolean isPrice(String word) {
        if (word.length() < 2 || word.charAt(0) != '$') return false;
        for (int i = 1; i < word.length(); i++) {
            if (!Character.isDigit(word.charAt(i))) return false;
        }
        return true;
    }
}
