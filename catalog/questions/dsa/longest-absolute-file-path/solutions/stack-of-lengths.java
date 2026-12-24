class Solution {
    public int lengthLongestPath(String listing) {
        int best = 0;
        List<Integer> lengths = new ArrayList<>();   // lengths.get(d) is the path length of the latest directory at depth d
        String[] lines = listing.split("\n", -1);
        for (String line : lines) {
            int depth = 0;
            while (depth < line.length() && line.charAt(depth) == '\t') depth++;
            String name = line.substring(depth);
            while (lengths.size() > depth) lengths.remove(lengths.size() - 1);
            int length = (depth > 0 ? lengths.get(depth - 1) + 1 : 0) + name.length();
            if (name.indexOf('.') >= 0) best = Math.max(best, length);
            else lengths.add(length);
        }
        return best;
    }
}
