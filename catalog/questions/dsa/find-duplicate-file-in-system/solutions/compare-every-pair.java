class Solution {
    public List<List<String>> findDuplicate(String[] paths) {
        List<String[]> files = new ArrayList<>();
        for (String line : paths) {
            String[] parts = line.split(" ");
            String directory = parts[0];
            for (int k = 1; k < parts.length; k++) {
                String item = parts[k];
                int open = item.indexOf('(');
                // drop the closing bracket
                files.add(new String[] {directory + "/" + item.substring(0, open), item.substring(open + 1, item.length() - 1)});
            }
        }
        List<List<String>> groups = new ArrayList<>();
        Set<Integer> taken = new HashSet<>();
        for (int i = 0; i < files.size(); i++) {
            if (taken.contains(i)) continue;  // already in an earlier file's group
            int first = i;
            String path = files.get(first)[0];
            String content = files.get(first)[1];
            List<String> group = new ArrayList<>();
            group.add(path);
            for (int j = first + 1; j < files.size(); j++) {
                if (files.get(j)[1].equals(content)) {
                    group.add(files.get(j)[0]);
                    taken.add(j);
                }
            }
            if (group.size() > 1) groups.add(group);
        }
        return groups;
    }
}
