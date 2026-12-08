class Solution {
    public String findReplaceString(String s, int[] indices, String[] sources, String[] targets) {
        // Start index -> {source, target}, only for edits whose source really is there.
        TreeMap<Integer, String[]> edits = new TreeMap<>();
        for (int j = 0; j < indices.length; j++) {
            if (s.startsWith(sources[j], indices[j])) {
                edits.put(indices[j], new String[]{sources[j], targets[j]});
            }
        }
        StringBuilder out = new StringBuilder();
        int pos = 0;
        for (Map.Entry<Integer, String[]> edit : edits.entrySet()) {
            int i = edit.getKey();
            out.append(s, pos, i);
            out.append(edit.getValue()[1]);
            pos = i + edit.getValue()[0].length();
        }
        out.append(s.substring(pos));
        return out.toString();
    }
}
