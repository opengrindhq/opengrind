class Solution {
    public String[] reorderLogFiles(String[] logs) {
        List<String> wordLogs = new ArrayList<>();
        List<String> numberLogs = new ArrayList<>();
        for (String log : logs) {
            String text = log.substring(log.indexOf(' ') + 1); // everything after the identifier
            char first = text.charAt(0);
            if (Character.isDigit(first)) numberLogs.add(log);
            else wordLogs.add(log);
        }
        List<String> ordered = new ArrayList<>(wordLogs);
        ordered.sort((a, b) -> {
            String[] keyA = key(a), keyB = key(b);
            // The text decides, the identifier breaks ties.
            int byText = keyA[0].compareTo(keyB[0]);
            return byText != 0 ? byText : keyA[1].compareTo(keyB[1]);
        });
        // The number lines were never sorted.
        List<String> joined = new ArrayList<>(ordered);
        joined.addAll(numberLogs);
        return joined.toArray(new String[0]);
    }

    private String[] key(String log) {
        int space = log.indexOf(' ');
        String identifier = log.substring(0, space), text = log.substring(space + 1);
        return new String[] {text, identifier};
    }
}
