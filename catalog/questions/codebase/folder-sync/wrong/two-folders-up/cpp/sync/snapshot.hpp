// A snapshot: what one folder holds, one line per file, written by the scanner on that disk.
//
//     photos/2024/beach.jpg 2483921 1730000000 9f3a12bc
//     photos/empty/
//
// A file's line has four fields split by spaces: its path, its size in bytes, when it was last
// modified (whole seconds since 1970) and a fingerprint of its content. A line that ends in '/' is
// a folder. The scanner writes one only for a folder that holds nothing, since a folder that holds
// something shows in the paths inside it. Blank lines are skipped.
#pragma once

#include <map>
#include <set>
#include <stdexcept>
#include <string>
#include <vector>

#include "paths.hpp"

struct SnapshotError : std::runtime_error {
    int number;
    SnapshotError(int number, const std::string& line, const std::string& why)
        : std::runtime_error("line " + std::to_string(number) + ": " + why + ": '" + line + "'"), number(number) {}
};

struct FileEntry {
    std::string path;         // as the snapshot spells it
    long long size;           // bytes
    long long mtime;          // seconds since 1970
    std::string fingerprint;  // look at it through a FingerprintReader, which counts what it reads
    std::string key;          // what the file is found by: its folded path

    FileEntry(std::string path, long long size, long long mtime, std::string fingerprint)
        : path(std::move(path)), size(size), mtime(mtime), fingerprint(std::move(fingerprint)), key(paths::fold(this->path)) {}
};

class Snapshot {
public:
    std::map<std::string, FileEntry> files;  // folded path -> file
    std::set<std::string> folders;           // every folder the snapshot has, as spelled

    void addFile(const FileEntry& entry) {
        if (files.count(entry.key) > 0) throw std::invalid_argument(entry.path + " is in the snapshot twice");
        files.emplace(entry.key, entry);
        addFolder(paths::parent(entry.path));
    }

    void addFolder(const std::string& path) {
        if (path.empty()) return;
        folders.insert(path);
        if (!paths::parent(path).empty()) folders.insert(paths::parent(path));
    }

    long long totalSize() const {
        long long total = 0;
        for (const auto& item : files) total += item.second.size;
        return total;
    }

    std::size_t size() const {
        return files.size();
    }
};

namespace snapshot_detail {

inline bool isSpace(char c) {
    return c == ' ' || c == '\t' || c == '\n' || c == '\r' || c == '\v' || c == '\f';
}

inline std::string strip(const std::string& text) {
    std::size_t from = 0, to = text.size();
    while (from < to && isSpace(text[from])) from++;
    while (to > from && isSpace(text[to - 1])) to--;
    return text.substr(from, to - from);
}

inline std::vector<std::string> lines(const std::string& text) {
    std::vector<std::string> out;
    std::string current;
    for (std::size_t i = 0; i < text.size(); i++) {
        char c = text[i];
        if (c == '\n' || c == '\r') {
            if (c == '\r' && i + 1 < text.size() && text[i + 1] == '\n') i++;
            out.push_back(current);
            current.clear();
        } else {
            current += c;
        }
    }
    if (!current.empty()) out.push_back(current);
    return out;
}

inline std::vector<std::string> fields(const std::string& line) {
    std::vector<std::string> out;
    std::string current;
    for (char c : line) {
        if (isSpace(c)) {
            if (!current.empty()) out.push_back(current);
            current.clear();
        } else {
            current += c;
        }
    }
    if (!current.empty()) out.push_back(current);
    return out;
}

inline bool isWholeNumber(const std::string& text) {
    if (text.empty() || text.size() > 18) return false;
    for (char c : text) {
        if (c < '0' || c > '9') return false;
    }
    return true;
}

}  // namespace snapshot_detail

inline FileEntry parseFileLine(const std::string& line) {
    std::vector<std::string> fields = snapshot_detail::fields(line);
    if (fields.size() != 4) throw std::invalid_argument("expected 4 fields, found " + std::to_string(fields.size()));
    if (auto why = paths::problem(fields[0])) throw std::invalid_argument(*why);
    if (!snapshot_detail::isWholeNumber(fields[1]) || !snapshot_detail::isWholeNumber(fields[2])) {
        throw std::invalid_argument("size and time are whole numbers");
    }
    return FileEntry(fields[0], std::stoll(fields[1]), std::stoll(fields[2]), fields[3]);
}

// The snapshot written as text, one line per file or empty folder.
inline Snapshot parseSnapshot(const std::string& text) {
    Snapshot snapshot;
    int number = 0;
    for (const std::string& raw : snapshot_detail::lines(text)) {
        number++;
        std::string line = snapshot_detail::strip(raw);
        if (line.empty()) continue;
        if (line.back() == '/') {
            std::string path = line.substr(0, line.size() - 1);
            if (auto why = paths::problem(path)) throw SnapshotError(number, line, *why);
            snapshot.addFolder(path);
            continue;
        }
        try {
            snapshot.addFile(parseFileLine(line));
        } catch (const std::invalid_argument& e) {
            throw SnapshotError(number, line, e.what());
        }
    }
    return snapshot;
}
