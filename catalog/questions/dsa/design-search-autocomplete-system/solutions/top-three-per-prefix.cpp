#include <algorithm>
#include <map>
#include <string>
#include <vector>
using namespace std;

class AutocompleteSystem {
    struct Node {
        map<char, Node*> next;
        vector<const string*> best;  // the best three stored sentences that start with this node's letters
    };

    map<string, int> counts;  // each sentence is kept once, here; the lists point to it
    Node* root = new Node();
    string typed;
    Node* node = root;  // where the typed text leads, or nullptr when no stored sentence starts with it

    void add(const string& text, int extra) {
        counts[text] += extra;
        const string* sentence = &counts.find(text)->first;
        Node* node = root;
        // Only this sentence's count changed, so only the lists on its own path can change.
        for (char ch : *sentence) {
            Node*& child = node->next[ch];
            if (child == nullptr) child = new Node();
            node = child;
            vector<const string*>& best = node->best;
            if (find(best.begin(), best.end(), sentence) == best.end()) best.push_back(sentence);
            sort(best.begin(), best.end(), [this](const string* a, const string* b) {
                int countA = counts.at(*a), countB = counts.at(*b);
                if (countA != countB) return countA > countB;
                return *a < *b;
            });
            if (best.size() > 3) best.pop_back();
        }
    }

public:
    AutocompleteSystem(vector<string>& sentences, vector<int>& times) {
        for (size_t i = 0; i < sentences.size(); i++) add(sentences[i], times[i]);
    }

    vector<string> input(char c) {
        if (c == '#') {
            add(typed, 1);
            typed.clear();
            node = root;
            return {};
        }
        typed += c;
        if (node != nullptr) {
            auto found = node->next.find(c);
            node = found == node->next.end() ? nullptr : found->second;
        }
        if (node == nullptr) return {};
        vector<string> answer;
        for (const string* sentence : node->best) answer.push_back(*sentence);
        return answer;
    }
};
