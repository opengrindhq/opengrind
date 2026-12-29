#include <queue>
#include <string>
#include <vector>
using namespace std;

struct Place {
    string name;
    int score;
};

// True when a ranks above b.
struct Better {
    bool operator()(const Place& a, const Place& b) const {
        if (a.score != b.score) return a.score > b.score;
        return a.name < b.name;
    }
};

// True when a ranks below b.
struct Worse {
    bool operator()(const Place& a, const Place& b) const {
        return Better()(b, a);
    }
};

class SORTracker {
    // top holds the best k places after k queries, with the worst of them on top.
    priority_queue<Place, vector<Place>, Better> top;
    // rest holds every other place, with the best of them on top.
    priority_queue<Place, vector<Place>, Worse> rest;

public:
    SORTracker() {}

    void add(string name, int score) {
        // The new place joins the best side, and the worst place there crosses to the rest.
        top.push({name, score});
        Place moved = top.top();
        top.pop();
        rest.push(moved);
    }

    string get() {
        // The best of the rest crosses to the best side, which now ends at the position asked for.
        Place best = rest.top();
        rest.pop();
        top.push(best);
        return top.top().name;
    }
};
