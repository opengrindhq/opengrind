Build a file system that lives in memory. It has folders and files, and every path starts at the root, written `/`.

Implement the class `FileSystem`:

- `FileSystem()` creates an empty file system that holds only the root folder, `/`.
- `ls(path)` lists what is at `path`. If `path` is a file, return a list holding only the file's name. If `path` is a folder, return the names of the folders and files directly inside it, sorted in lexicographic order.
- `mkdir(path)` creates the folder at `path`, along with any folders above it that do not exist yet. Nothing exists yet at `path`.
- `add_content_to_file(file_path, content)` writes `content` to the file at `file_path`. If the file does not exist, it creates the file. If it already exists, `content` is added to the end of the text it holds. The folder that will hold the file already exists.
- `read_content_from_file(file_path)` returns all the text stored in the file at `file_path`.

Every path is absolute. It starts with `/`, its names are separated by `/`, and it does not end with `/` unless it is the root. Every name uses only lowercase English letters, and no two entries in the same folder share a name. Calls only ask for paths that exist, except where the rules above say otherwise.

## Constraints

- `1 <= path.length, file_path.length <= 100`
- `1 <= content.length <= 50`
- In total, at most 300 calls are made to `ls`, `mkdir`, `add_content_to_file` and `read_content_from_file`.
