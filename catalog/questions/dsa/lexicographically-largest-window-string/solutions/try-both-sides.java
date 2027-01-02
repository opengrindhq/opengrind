class Solution {
    public String largestWindowString(String s) {
        String answer = s.isEmpty() ? "" : best(s);
        return answer;
    }

    // Largest string that can be built from a window that isn't empty.
    private String best(String window) {
        char top = window.charAt(0);
        for (char letter : window.toCharArray()) top = (char) Math.max(top, letter);
        String result = "";
        for (int i = 0; i < window.length(); i++) {
            if (window.charAt(i) != top) continue;
            String rest = "";
            for (String side : new String[] {"left", "right"}) {
                String kept = side.equals("left") ? window.substring(0, i) : window.substring(i + 1);
                if (kept.isEmpty()) continue;
                String built = best(kept);
                if (built.compareTo(rest) > 0) rest = built;
            }
            String candidate = top + rest;
            if (candidate.compareTo(result) > 0) result = candidate;
        }
        return result;
    }
}
