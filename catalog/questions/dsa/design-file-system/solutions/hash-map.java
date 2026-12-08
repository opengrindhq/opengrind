class FileSystem {
    private final HashMap<String, Integer> values = new HashMap<>();

    public boolean createPath(String path, int value) {
        if (values.containsKey(path)) return false;
        String parent = path.substring(0, path.lastIndexOf('/'));
        if (parent.isEmpty()) parent = "/";
        if (!parent.equals("/") && !values.containsKey(parent)) return false;
        values.put(path, value);
        return true;
    }

    public int get(String path) {
        return values.getOrDefault(path, -1);
    }
}
