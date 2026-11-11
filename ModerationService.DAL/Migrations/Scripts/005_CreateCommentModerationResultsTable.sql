create table if not exists comment_moderation_results(
    id serial primary key,
    comment_id int not null,
    status int not null,
    retry_count int not null default 0,
    rejection_reason text null,
    moderated_at timestamp with time zone not null default current_timestamp
);