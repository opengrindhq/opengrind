import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.Deque;
import java.util.List;

/** Owns every folder and file, and walks them. */
class FileTree {
    private final Folder root = new Folder("", "/");

    /** The names in a path, or null if the path is not valid. The root has no names. */
    private static List<String> parts(String path) {
        if (path.equals("/")) {
            return new ArrayList<>();
        }
        if (!path.startsWith("/") || path.endsWith("/")) {
            return null;
        }
        List<String> names = Arrays.asList(path.substring(1).split("/", -1));
        for (String name : names) {
            if (name.isEmpty()) {
                return null;
            }
        }
        return names;
    }

    boolean addDir(String path) {
        List<String> names = parts(path);
        Folder parent = freeSlot(names);
        if (parent == null) {
            return false;
        }
        String name = names.get(names.size() - 1);
        parent.folders.put(name, new Folder(name, childPath(parent, name)));
        return true;
    }

    boolean addFile(String path, long size) {
        if (size < 0) {
            return false;
        }
        List<String> names = parts(path);
        Folder parent = freeSlot(names);
        if (parent == null) {
            return false;
        }
        String name = names.get(names.size() - 1);
        parent.files.put(name, new FileEntry(name, childPath(parent, name), size));
        return true;
    }

    Folder folderAt(String path) {
        List<String> names = parts(path);
        if (names == null) {
            return null;
        }
        Folder folder = root;
        for (String name : names) {
            folder = folder.folders.get(name);
            if (folder == null) {
                return null;
            }
        }
        return folder;
    }

    boolean setReadable(String path, boolean readable) {
        Folder folder = folderAt(path);
        if (folder == null || folder.readable == readable) {
            return false;
        }
        folder.readable = readable;
        return true;
    }

    /** The paths of the matching files below root, sorted. Unreadable folders are skipped. */
    List<String> walk(String rootPath, Criterion criterion) {
        List<String> found = new ArrayList<>();
        Folder start = folderAt(rootPath);
        if (start == null) {
            return found;
        }
        Deque<Folder> pending = new ArrayDeque<>();
        pending.push(start);
        while (!pending.isEmpty()) {
            Folder folder = pending.pop();
            if (!folder.readable) {
                continue;
            }
            for (FileEntry file : folder.files.values()) {
                if (criterion.matches(file)) {
                    found.add(file.path);
                }
            }
            for (Folder child : folder.folders.values()) {
                pending.push(child);
            }
        }
        Collections.sort(found);
        return found;
    }

    List<String> unreadableUnder(String rootPath) {
        List<String> found = new ArrayList<>();
        Folder start = folderAt(rootPath);
        if (start == null) {
            return found;
        }
        Deque<Folder> pending = new ArrayDeque<>();
        pending.push(start);
        while (!pending.isEmpty()) {
            Folder folder = pending.pop();
            if (!folder.readable) {
                found.add(folder.path);
                continue;
            }
            for (Folder child : folder.folders.values()) {
                pending.push(child);
            }
        }
        Collections.sort(found);
        return found;
    }

    /** The parent folder where a new name can go, or null. */
    private Folder freeSlot(List<String> names) {
        if (names == null || names.isEmpty()) {
            return null;
        }
        Folder parent = root;
        for (int i = 0; i < names.size() - 1; i++) {
            parent = parent.folders.get(names.get(i));
            if (parent == null) {
                return null;
            }
        }
        String last = names.get(names.size() - 1);
        if (parent.folders.containsKey(last) || parent.files.containsKey(last)) {
            return null;
        }
        return parent;
    }

    private static String childPath(Folder parent, String name) {
        return parent.path.equals("/") ? "/" + name : parent.path + "/" + name;
    }
}
