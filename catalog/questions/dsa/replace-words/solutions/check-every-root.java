class Solution {
    public String replaceWords(String[] dictionary, String sentence) {
        String[] words = sentence.split(" ");
        StringBuilder out = new StringBuilder();
        for (String word : words) {
            String best = null;
            for (String root : dictionary) {
                if (root.length() > word.length()) continue;
                boolean matched = true;
                for (int i = 0; i < root.length(); i++) {
                    if (word.charAt(i) != root.charAt(i)) {
                        matched = false;
                        break;
                    }
                }
                if (matched && (best == null || root.length() < best.length())) best = root;
            }
            if (out.length() > 0) out.append(' ');
            out.append(best != null ? best : word);
        }
        return out.toString();
    }
}
