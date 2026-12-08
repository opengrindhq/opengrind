This tool keeps a backup folder in step with a working folder. It never looks at the disks itself. A scanner on each disk writes a snapshot, one for the working folder (the source) and one for the backup (the target), and the tool works out the plan that makes the target match the source: the folders to make, the files to rename, copy and delete, and the folders to remove.

A snapshot has one line per file, four fields split by spaces: its path, its size in bytes, when it was last modified (whole seconds) and a fingerprint of its content, such as `photos/beach.jpg 2483921 1730000000 9f3a12bc`. Two files hold the same content exactly when they have the same size and the same fingerprint. A line that ends in `/`, such as `photos/empty/`, is a folder. Paths are relative, split by `/`, and hold no spaces. Blank lines are skipped.

Reading a fingerprint is the slow part of a sync, since on a real disk it means reading the whole file. So the tool counts every fingerprint it reads.

The rules a plan follows:

- **Case.** The backup disk doesn't tell upper case from lower case, so two paths that differ only in case are the same path. A file or folder whose path differs only in case between the two sides is the same file or folder, so the case alone never puts a line in the plan. Within one snapshot, no two paths differ only in case.
- **Folders.** A folder exists in a snapshot when the snapshot lists it, or when a file or listed folder is inside it, at any depth. A folder the source has and the target lacks is made, even when it is empty; a folder the target has and the source lacks is removed. A path is never a file on one side and a folder on the other.
- **Changed files.** A file at the same path on both sides is copied when its content differs. Two empty files always hold the same content, whatever their fingerprints. The modified time is never compared: copying a file can keep its time or change it, depending on the system, so a file whose time changed and whose content didn't is left alone.
- **New and gone files.** A file only in the source is copied, and a file only in the target is deleted, unless they make a rename.
- **Renames.** A file only in the target and a file only in the source that hold the same content make a rename: the target's file is renamed to the new path, which sends no bytes. Each file is in at most one rename. Empty files, of size 0, are never renamed. When files could pair up in more than one way, the pairs are taken in this order: first every pair whose two files are in the same folder (exactly the same folder, not one inside the other; the files at the top are all in one folder, the top; folders match ignoring case), then every other pair; within each group, in order of the new path, then of the old path. A pair is skipped when one of its files is already in a rename.
- **Order.** The plan lists `mkdir` lines first, in order of path, so a folder comes before the folders inside it. Then `rename` lines in order of the new path, then `copy` lines, then `delete` lines, each in order of path. Then `rmdir` lines, in reverse order of path, so a folder comes after the folders inside it. Paths are put in order as text after turning them to lower case, so `notes/a.txt` comes before `notes/B.txt`.

Each line names the paths as the side it comes from spells them: the source's spelling for `mkdir`, `copy` and a rename's new path, the target's for `delete`, `rmdir` and a rename's old path. The lines are `mkdir <path>`, `rename <old path> <new path>`, `copy <path>`, `delete <path>` and `rmdir <path>`.

Users have reported wrong plans. The team also wants to sync whole drives, where reading every fingerprint takes hours.

You've joined the team that owns it. The tests call `FolderSync` in `{{path:tool}}`:

- `{{sig:load_source}}` and `{{sig:load_target}}` take the whole text of a snapshot, in place of that side's last one.
- `{{sig:plan}}` returns the plan's lines, as a list.
- `{{sig:fingerprints_read}}` returns how many fingerprints the last plan read, or 0 before any plan.
