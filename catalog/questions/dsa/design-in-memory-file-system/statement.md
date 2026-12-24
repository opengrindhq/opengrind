Build a file system that lives in memory. It has folders and files, and every path starts at the root folder, written `/`.

Implement the class `FileSystem`:

- `FileSystem()` creates a file system that holds only the root folder.
- `ls(path)` returns a list of names. If `path` is a file, the list holds only the file's name. If `path` is a folder, it holds the names of the folders and files directly inside it, in lexicographic (dictionary) order. An empty folder gives an empty list.
- `mkdir(path)` creates the folder at `path`, and any folders above it that do not exist yet. Nothing exists yet at `path` itself.
- `add_content_to_file(file_path, content)` adds `content` to the end of the text in the file at `file_path`. If the file does not exist, it is created with `content` as its text. The folder that will hold the file already exists.
- `read_content_from_file(file_path)` returns all the text in the file at `file_path`.

A test's first call makes the `FileSystem`. Then it calls the methods in order and checks what each one returns. The picture below shows the calls of the fourth example.

<figure data-figure="question"></figure>

Names in a path are separated by `/`, and only the root's path ends with `/`. Names and `content` use only lowercase English letters and digits. No two entries in the same folder share a name. `ls` and `read_content_from_file` are only given paths that exist.

## Constraints

- `1 <= path.length, file_path.length <= 100`
- `1 <= content.length <= 50`
- At most 300 calls in total to `ls`, `mkdir`, `add_content_to_file` and `read_content_from_file`.
