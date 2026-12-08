class Solution {
    public String[] reorderLogFiles(String[] logs) {
        List<String> words = new ArrayList<>();
        List<String> numbers = new ArrayList<>();
        for (String log : logs) {
            char first = log.charAt(log.indexOf(' ') + 1);
            if (Character.isDigit(first)) numbers.add(log);
            else words.add(log);
        }
        words.sort((a, b) -> {
            int sa = a.indexOf(' '), sb = b.indexOf(' ');
            int byText = a.substring(sa + 1).compareTo(b.substring(sb + 1));
            if (byText != 0) return byText;
            return a.substring(0, sa).compareTo(b.substring(0, sb));
        });
        words.addAll(numbers);
        return words.toArray(new String[0]);
    }
}
