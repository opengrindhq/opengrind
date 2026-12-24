class FileSystem {
    private final Set<String> folders = new HashSet<>(List.of("/"));
    private final Map<String, String> contents = new HashMap<>();

    public List<String> ls(String path) {
        List<String> names = new ArrayList<>();
        if (contents.containsKey(path)) {
            names.add(path.substring(path.lastIndexOf('/') + 1));
            return names;
        }
        String prefix = path.equals("/") ? "/" : path + "/";
        List<String> paths = new ArrayList<>(folders);
        paths.addAll(contents.keySet());
        for (String stored : paths) {
            boolean below = !stored.equals(path) && stored.startsWith(prefix);
            String rest = below ? stored.substring(prefix.length()) : "";
            boolean direct = below && !rest.contains("/"); // a slash means it sits deeper
            if (direct) names.add(rest);
        }
        Collections.sort(names);
        return names;
    }

    public void mkdir(String path) {
        for (int i = 1; i < path.length(); i++) {
            if (path.charAt(i) == '/') folders.add(path.substring(0, i));
        }
        folders.add(path);
    }

    public void addContentToFile(String filePath, String content) {
        contents.put(filePath, contents.getOrDefault(filePath, "") + content);
    }

    public String readContentFromFile(String filePath) {
        return contents.get(filePath);
    }
}
