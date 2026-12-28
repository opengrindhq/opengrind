class Solution {
    public String largestWordCount(String[] messages, String[] senders) {
        Map<String, Integer> counts = new HashMap<>();
        for (int i = 0; i < messages.length; i++) {
            int spaces = 0;
            for (char c : messages[i].toCharArray()) {
                if (c == ' ') spaces++;
            }
            int words = spaces + 1;  // one space between each word and the next
            counts.merge(senders[i], words, Integer::sum);
        }

        String best = "";
        int bestCount = 0;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String name = entry.getKey();
            int total = entry.getValue();
            if (total > bestCount || (total == bestCount && name.compareTo(best) > 0)) {
                best = name;
                bestCount = total;
            }
        }
        return best;
    }
}
