class FileSystem {
    private static class Folder {
        final TreeMap<String, Folder> folders = new TreeMap<>();
        final TreeMap<String, String> files = new TreeMap<>();
    }

    private final Folder root = new Folder();

    private String[] split(String path) {
        if (path.equals("/")) return new String[0];
        return path.substring(1).split("/");
    }

    private Folder folderAt(String[] parts, int count) {
        Folder node = root;
        for (int i = 0; i < count; i++) node = node.folders.get(parts[i]);
        return node;
    }

    public List<String> ls(String path) {
        String[] parts = split(path);
        List<String> out = new ArrayList<>();
        if (parts.length > 0) {
            String last = parts[parts.length - 1];
            if (folderAt(parts, parts.length - 1).files.containsKey(last)) {
                out.add(last);
                return out;
            }
        }
        Folder node = folderAt(parts, parts.length);
        out.addAll(node.folders.keySet());
        out.addAll(node.files.keySet());
        Collections.sort(out);
        return out;
    }

    public void mkdir(String path) {
        Folder node = root;
        for (String part : split(path)) {
            node = node.folders.computeIfAbsent(part, k -> new Folder());
        }
    }

    public void addContentToFile(String filePath, String content) {
        String[] parts = split(filePath);
        Folder holder = folderAt(parts, parts.length - 1);
        String last = parts[parts.length - 1];
        holder.files.put(last, holder.files.getOrDefault(last, "") + content);
    }

    public String readContentFromFile(String filePath) {
        String[] parts = split(filePath);
        return folderAt(parts, parts.length - 1).files.get(parts[parts.length - 1]);
    }
}
