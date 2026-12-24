class Solution {
    public String findReplaceString(String s, int[] indices, String[] sources, String[] targets) {
        // Start position -> {source, target}, only for edits whose source really is there in s.
        // A TreeMap hands them back in order of start position.
        TreeMap<Integer, String[]> edits = new TreeMap<>();
        for (int j = 0; j < indices.length; j++) {
            boolean matched = s.startsWith(sources[j], indices[j]);
            if (matched) {
                edits.put(indices[j], new String[]{sources[j], targets[j]});
            }
        }
        StringBuilder pieces = new StringBuilder();
        int pos = 0; // everything in s before pos is already dealt with
        for (Map.Entry<Integer, String[]> edit : edits.entrySet()) {
            int start = edit.getKey();
            int length = edit.getValue()[0].length();
            String newText = edit.getValue()[1];
            int end = start + length;
            String untouched = s.substring(pos, start);
            pieces.append(untouched);
            pos = end; // past the source
            pieces.append(newText);
        }
        String untouched = s.substring(pos);
        pieces.append(untouched);
        return pieces.toString();
    }
}
