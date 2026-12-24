#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int expressiveWords(string s, vector<string>& words) {
        int count = 0;
        for (const string& word : words) {
            if (reach(s, split(word), "", 0)) count++;
        }
        return count;
    }

private:
    vector<pair<char, int>> split(const string& text) {
        vector<pair<char, int>> out;
        for (char ch : text) {
            if (!out.empty() && out.back().first == ch) {
                out.back().second++;
            } else {
                out.push_back({ch, 1});
            }
        }
        return out;
    }

    // built holds the runs before run i, each at the size chosen for it.
    bool reach(const string& s, const vector<pair<char, int>>& runs, const string& built, size_t i) {
        if (i == runs.size()) return built == s;
        char letter = runs[i].first;
        int length = runs[i].second;
        int room = (int)s.size() - (int)built.size();
        for (int size = length; size <= room; size++) {
            // A run keeps its size, or grows to three letters or more.
            if (size == length || size >= 3) {
                if (reach(s, runs, built + string(size, letter), i + 1)) return true;
            }
        }
        return false;
    }
};
