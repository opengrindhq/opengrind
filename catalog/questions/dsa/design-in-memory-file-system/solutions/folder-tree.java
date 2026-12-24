class FileSystem {
    private static class Folder {
        final Map<String, Folder> folders = new HashMap<>();
        final Map<String, String> files = new HashMap<>();
    }

    private final Folder root = new Folder();

    private String[] split(String path) {
        if (path.equals("/")) return new String[0];
        return path.substring(1).split("/");
    }

    private Folder folderAt(String[] names, int count) {
        Folder node = root;
        for (int i = 0; i < count; i++) node = node.folders.get(names[i]);
        return node;
    }

    private Folder child(Folder parent, String name) {
        boolean missing = !parent.folders.containsKey(name);
        if (missing) parent.folders.put(name, new Folder());
        Folder below = parent.folders.get(name);
        return below;
    }

    public List<String> ls(String path) {
        String[] names = split(path);
        List<String> listing = new ArrayList<>();
        if (names.length > 0) {
            String last = names[names.length - 1];
            Folder above = folderAt(names, names.length - 1);
            if (above.files.containsKey(last)) {
                listing.add(last);
                return listing;
            }
        }
        Folder folder = folderAt(names, names.length);
        listing.addAll(folder.folders.keySet());
        listing.addAll(folder.files.keySet());
        Collections.sort(listing);
        return listing;
    }

    public void mkdir(String path) {
        String[] names = split(path);
        Folder here = root;
        for (String name : names) here = child(here, name);
    }

    public void addContentToFile(String filePath, String content) {
        String[] names = split(filePath);
        Folder holder = folderAt(names, names.length - 1);
        String file = names[names.length - 1];
        String old = holder.files.getOrDefault(file, "");
        holder.files.put(file, old + content);
    }

    public String readContentFromFile(String filePath) {
        String[] names = split(filePath);
        Folder holder = folderAt(names, names.length - 1);
        String file = names[names.length - 1];
        return holder.files.get(file);
    }
}
