class Solution {
    public int lengthLongestPath(String listing) {
        int best = 0;
        List<String> names = new ArrayList<>();
        String[] lines = listing.split("\n", -1);
        for (String line : lines) {
            int depth = 0;
            while (depth < line.length() && line.charAt(depth) == '\t') depth++;
            String name = line.substring(depth);
            names = new ArrayList<>(names.subList(0, depth));
            names.add(name);
            String path = String.join("/", names);   // the whole path, written out again
            if (name.indexOf('.') >= 0) best = Math.max(best, path.length());
        }
        return best;
    }
}
