#include <array>
#include <string>
#include <vector>
using namespace std;

class StreamChecker {
    // A trie over the words read backwards. next[node][c] is -1 when there is no such child.
    vector<array<int, 26>> next;
    vector<bool> ends;
    vector<char> stream;

    int newNode() {
        array<int, 26> empty;
        empty.fill(-1);
        next.push_back(empty);
        ends.push_back(false);
        return (int)next.size() - 1;
    }

public:
    StreamChecker(vector<string>& words) {
        newNode();
        for (const string& w : words) {
            int node = 0;
            for (int i = (int)w.size() - 1; i >= 0; i--) {
                int c = w[i] - 'a';
                if (next[node][c] == -1) {
                    int created = newNode();
                    next[node][c] = created;
                }
                node = next[node][c];
            }
            ends[node] = true;
        }
    }

    bool query(char letter) {
        stream.push_back(letter);
        int node = 0;
        for (int length = 1; length <= (int)stream.size(); length++) {
            int start = (int)stream.size() - length;
            char ch = stream[start];  // the newest letter first, then older ones
            int child = next[node][ch - 'a'];
            if (child == -1) return false;  // no word ends with these letters, so no longer ending can match
            node = child;
            if (ends[node]) return true;
        }
        return false;
    }
};
