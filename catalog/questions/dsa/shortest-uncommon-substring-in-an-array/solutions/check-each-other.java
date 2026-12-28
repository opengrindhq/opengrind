class Solution {
    public List<String> shortestSubstrings(String[] arr) {
        List<String> answer = new ArrayList<>();
        for (int i = 0; i < arr.length; i++) {
            String w = arr[i];
            // Try each length in turn, checking every substring of w against every other string.
            List<String> found = new ArrayList<>();
            for (int length = 1; length <= w.length() && found.isEmpty(); length++) {
                for (int start = 0; start + length <= w.length(); start++) {
                    int end = start + length;
                    String sub = w.substring(start, end);
                    // The first other string that contains sub, or -1 when none does.
                    int holder = -1;
                    for (int j = 0; j < arr.length && holder < 0; j++) {
                        if (j != i && arr[j].contains(sub)) holder = j;
                    }
                    if (holder < 0) found.add(sub);
                }
            }
            answer.add(found.isEmpty() ? "" : Collections.min(found));
        }
        return answer;
    }
}
