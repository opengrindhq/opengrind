class FileSystem {
    private final HashMap<String, Integer> values = new HashMap<>();  // full path -> value

    public boolean createPath(String path, int value) {
        if (values.containsKey(path)) return false;
        int cut = path.lastIndexOf('/');
        String parent = cut == 0 ? "/" : path.substring(0, cut);
        if (!parent.equals("/") && !values.containsKey(parent)) return false;
        values.put(path, value);
        return true;
    }

    public int get(String path) {
        return values.getOrDefault(path, -1);
    }
}
