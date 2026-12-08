A choir splits its singers into sections, and a section can sit inside another section. Each row of `sections` is one section. `sits_under` holds the `section_id` of the section this one sits directly inside. It is NULL when nothing is above this section. A section has at most one `sits_under`. Every value that is not NULL names a row of `sections`. No section sits inside itself, directly or through other sections. The table may be empty.

Label every section with one of three kinds:

Root: nothing is above the section, so `sits_under` is NULL. This holds even when the section holds no other section.

Inner: something is above the section, and at least one section sits inside it.

Leaf: something is above the section, and no section sits inside it.

Return every section with its `section_id`, its `section_name` and its kind.

## Output

Three columns: `section_id`, `section_name`, `node_type`. `node_type` is `Root`, `Inner` or `Leaf`. One row for each section, in ascending order of `section_id`. Each section appears once.
