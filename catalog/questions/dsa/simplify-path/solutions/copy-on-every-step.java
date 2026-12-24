class Solution {
    public String simplifyPath(String path) {
        List<String> names = new ArrayList<>();
        String[] parts = path.split("/");
        for (String part : parts) {
            if (part.isEmpty() || part.equals(".")) {
                continue;
            }
            List<String> copy = new ArrayList<>(names);
            if (part.equals("..")) {
                if (!copy.isEmpty()) { // at the root there is no name to leave out
                    copy.remove(copy.size() - 1);
                }
            } else {
                copy.add(part);
            }
            names = copy;
        }
        return "/" + String.join("/", names);
    }
}
