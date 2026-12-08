#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class FileSystem {
    struct Folder {
        map<string, Folder*> folders;
        map<string, string> files;
    };
    Folder* root;

    vector<string> split(const string& path) {
        vector<string> parts;
        string current;
        for (char c : path) {
            if (c == '/') {
                if (!current.empty()) parts.push_back(current);
                current.clear();
            } else {
                current += c;
            }
        }
        if (!current.empty()) parts.push_back(current);
        return parts;
    }

    Folder* folderAt(const vector<string>& parts, size_t count) {
        Folder* node = root;
        for (size_t i = 0; i < count; i++) node = node->folders[parts[i]];
        return node;
    }

public:
    FileSystem() { root = new Folder(); }

    vector<string> ls(string path) {
        vector<string> parts = split(path);
        if (!parts.empty()) {
            Folder* holder = folderAt(parts, parts.size() - 1);
            if (holder->files.count(parts.back())) return vector<string>{parts.back()};
        }
        Folder* node = folderAt(parts, parts.size());
        vector<string> out;
        for (auto& entry : node->folders) out.push_back(entry.first);
        for (auto& entry : node->files) out.push_back(entry.first);
        sort(out.begin(), out.end());
        return out;
    }

    void mkdir(string path) {
        Folder* node = root;
        for (const string& part : split(path)) {
            if (!node->folders.count(part)) node->folders[part] = new Folder();
            node = node->folders[part];
        }
    }

    void addContentToFile(string filePath, string content) {
        vector<string> parts = split(filePath);
        Folder* holder = folderAt(parts, parts.size() - 1);
        holder->files[parts.back()] += content;
    }

    string readContentFromFile(string filePath) {
        vector<string> parts = split(filePath);
        return folderAt(parts, parts.size() - 1)->files[parts.back()];
    }
};
